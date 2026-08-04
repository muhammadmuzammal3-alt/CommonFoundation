import React, { useState } from "react";
import Select from "react-select";
import { connect } from "react-redux";
import { toast } from "react-toastify";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import { Row, Container, Col, Button } from "reactstrap";
import {
  AvForm,
  AvField,
  AvCheckbox,
  AvCheckboxGroup,
} from "availity-reactstrap-validation";
import { servicePointsConstants, CONTACT_TYPE } from "../../../Constants";
import {
  customToast,
  allSharedComponents,
  addInvalidationProperty,
  removeValidationProperty,
} from "../../../../../shared";
import { SCREEN_ELEMENT_TYPES } from "../../../../../system";
import { servicePointsActions } from "../../../Redux/Actions";
import { CustomStyle } from "../../../../../shared/components/Multi-Select-Custom-Style/CustomStyle";

//You can extract any shared component needed from here.
const { Protect, FormInputWrapper } = allSharedComponents;

const { COMPONENT_NAME, SERVICE_POINTS_RELATED_CONTACT } =
  servicePointsConstants;

const ContactFormModal = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const [userStatus, setUserStatus] = useState(props.formModel.status);
  const [selectedContactType, setSelectedContactType] = useState(
    props.formModel.contactTypes.map((x) => x.id)
  );
  const [selectedOrganization, setSelectedOrganization] = useState(
    props.formModel.organizations
  );

  const handleSubmit = (event, values) => {
    if (
      values.mobile === "" &&
      values.email === "" &&
      values.telephone === ""
    ) {
      customToast(t("select_atleast_from_three_field"), toast.TYPE.ERROR);
      return;
    }
    // check null case to submit form
    if (selectedOrganization.length === 0) {
      return;
    }
    let locations = [];
    let servicePoints = [];
    let servicePointGroups = [];

    if (props.locations) {
      locations = props.locations.map((location) => location.id);
    }
    if (props.servicePoints) {
      servicePoints = props.servicePoints.map(
        (servicePoint) => servicePoint.id
      );
    }
    if (props.servicePointGroups) {
      servicePointGroups = props.servicePointGroups.map(
        (servicePointGroup) => servicePointGroup.id
      );
    }

    let dataToSend = {
      ...values,
      contactTypeIds: selectedContactType,
      organizationIds: selectedOrganization.map(
        (organization) => organization.id
      ),
      status: userStatus,
      locationIds: locations,
      servicePointIds: servicePoints,
      servicePointGroupIds: servicePointGroups,
    };

    // update case
    if (props.formModel.id) {
      props.updateContactItem(props.formModel.id, {
        ...props.formModel,
        ...dataToSend,
      });
    } //add case
    else {
      props.addContactItem({ ...dataToSend });
    }
  };

  const contactTypeHandler = (e) => {
    e.persist();
    const value = parseInt(e.target.value);
    // add to application list
    if (e.target.checked) {
      setSelectedContactType([...selectedContactType, value]);
    } else {
      // remove from application list
      setSelectedContactType(
        selectedContactType.filter((contactType) => contactType !== value)
      );
    }
  };

  return (
    <Container>
      <Row>
        <Col>
          <div className="form-height-without-tabs scrollable">
            <AvForm
              id="contactForm"
              className="form"
              onValidSubmit={handleSubmit}
            >
              <div className="tab__height row m-0 tabs_scrollable">
                <FormInputWrapper
                  isRequired
                  label="contacts_name"
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_contacts_name"
                >
                  <AvField
                    required
                    type="text"
                    name="name"
                    maxLength="50"
                    className="input-height"
                    value={props.formModel.name}
                  />
                </FormInputWrapper>
                <FormInputWrapper
                  isRequired
                  label="contacts_surname"
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_contacts_surname"
                >
                  <AvField
                    required
                    type="text"
                    name="surname"
                    maxLength="50"
                    className="input-height"
                    value={props.formModel.surname}
                  />
                </FormInputWrapper>
                <FormInputWrapper
                  label="organizations"
                  isRequired
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_organizaionId"
                >
                  <Select
                    isMulti
                    styles={CustomStyle}
                    name="organizaionId"
                    options={props.allOrganizations}
                    value={selectedOrganization}
                    onChange={(e) => {
                      setSelectedOrganization(e);
                    }}
                    maxMenuHeight={200}
                    getOptionLabel={(x) => t(x.name)}
                    getOptionValue={(x) => x.id}
                    className="z-index1"
                    classNamePrefix=""
                    onBlur={() =>
                      addInvalidationProperty(
                        selectedOrganization ? selectedOrganization : [],
                        5
                      )
                    }
                    onMenuOpen={() =>
                      removeValidationProperty(
                        selectedOrganization ? selectedOrganization : [],
                        0
                      )
                    }
                  />
                </FormInputWrapper>
                <FormInputWrapper
                  label="contacts_phoneNumber"
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_contacts_phoneNumber"
                >
                  <AvField
                    type="text"
                    name="mobile"
                    maxLength="50"
                    className="input-height"
                    value={props.formModel.mobile}
                  />
                </FormInputWrapper>
                <FormInputWrapper
                  label="contacts_email"
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_contacts_email"
                >
                  <AvField
                    type="email"
                    name="email"
                    maxLength="50"
                    className="input-height"
                    value={props.formModel.email}
                  />
                </FormInputWrapper>
                <FormInputWrapper
                  label="contacts_fixed_line"
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_contacts_fixed_line"
                >
                  <AvField
                    type="text"
                    maxLength="50"
                    name="telephone"
                    className="input-height"
                    value={props.formModel.telephone}
                  />
                </FormInputWrapper>
                <FormInputWrapper
                  isRequired
                  label="contacts_contact_type"
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_contact_type"
                >
                  <AvCheckboxGroup
                    required
                    name="contactTypes"
                    className="custom_checkbox"
                    value={selectedContactType}
                  >
                    <AvCheckbox
                      customInput
                      label={t("sp_operator")}
                      value={CONTACT_TYPE.SP_OPERATOR}
                      className="chkbox__rtl"
                      onClick={contactTypeHandler}
                    />
                    <AvCheckbox
                      customInput
                      label={t("project_manager")}
                      value={CONTACT_TYPE.PROJECT_MANAGER}
                      className="chkbox__rtl"
                      onClick={contactTypeHandler}
                    />
                    <AvCheckbox
                      customInput
                      label={t("location_manager")}
                      value={CONTACT_TYPE.LOCATION_MANAGER}
                      className="chkbox__rtl"
                      onClick={contactTypeHandler}
                    />
                    <AvCheckbox
                      customInput
                      label={t("helpdesk")}
                      value={CONTACT_TYPE.HELP_DESK}
                      className="chkbox__rtl"
                      onClick={contactTypeHandler}
                    />
                    <AvCheckbox
                      customInput
                      label={t("cit_operator")}
                      value={CONTACT_TYPE.CIT_OPERATOR}
                      className="chkbox__rtl"
                      onClick={contactTypeHandler}
                    />
                    <AvCheckbox
                      customInput
                      label={t("field_engineer")}
                      value={CONTACT_TYPE.FIELD_ENGINEER}
                      className="chkbox__rtl"
                      onClick={contactTypeHandler}
                    />
                    <AvCheckbox
                      customInput
                      label={t("cit_manager")}
                      value={CONTACT_TYPE.CIT_MANAGER}
                      className="chkbox__rtl"
                      onClick={contactTypeHandler}
                    />
                  </AvCheckboxGroup>
                </FormInputWrapper>
                <div className="col-md-6 col-sm-6 col-12">
                  <label
                    className="toggle-btn ml-0 mb-2"
                    htmlFor="userStatus_toggle"
                  >
                    <span className="toggle__label mr-0">
                      {t("contacts_user_status")}
                    </span>
                    <input
                      className="toggle-btn__input"
                      type="checkbox"
                      name="userStatus_toggle"
                      id="userStatus_toggle"
                      checked={userStatus}
                      onChange={() => setUserStatus(!userStatus)}
                    />
                    <span className="toggle-btn__input-label switch__button ml-3 mr-3" />
                  </label>
                </div>
              </div>
            </AvForm>
          </div>
          <hr />
          {spinner(SERVICE_POINTS_RELATED_CONTACT) > -1 ? (
            <div className="text-center">
              <div className="spinner">
                <LoadingIcon />
              </div>
            </div>
          ) : (
            <Protect
              itemType={SCREEN_ELEMENT_TYPES.BUTTON}
              itemName="btn_submit"
            >
              <Button
                type="submit"
                color="success"
                form="contactForm"
                className="submit-button"
                onClick={() => addInvalidationProperty(selectedOrganization, 5)}
                disabled={props.model.disabled}
              >
                {props.formModel.id ? t("update") : t("submit")}
              </Button>
            </Protect>
          )}
        </Col>
      </Row>
    </Container>
  );
};

const mapStateToProps = (state) => ({
  spinnerActions: state.system.spinnerActions,
  locations: state.contacts.locations,
  servicePoints: state.contacts.servicePoints,
  servicePointGroups: state.contacts.servicePointGroups,
  allOrganizations: state.organization.allOrganizations,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addContactItem: (data) => dispatch(servicePointsActions.addContactItem(data)),
  updateContactItem: (id, data) =>
    dispatch(servicePointsActions.updateContactItem(id, data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(ContactFormModal);
