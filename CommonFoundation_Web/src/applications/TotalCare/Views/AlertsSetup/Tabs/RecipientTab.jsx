import React, { useState, useEffect } from "react";
import Select from "react-select";
import { connect } from "react-redux";
import { toast } from "react-toastify";
import { useTranslation } from "react-i18next";
import ChevronLeftIcon from "mdi-react/ChevronLeftIcon";
import ChevronRightIcon from "mdi-react/ChevronRightIcon";
import { Container, Row, Col, Button } from "reactstrap";
import {
  AvForm,
  AvField,
  AvCheckbox,
  AvCheckboxGroup,
} from "availity-reactstrap-validation";
import { alertsSetupActions } from "../../../Redux/Actions";
import { SCREEN_ELEMENT_TYPES } from "../../../../../system";
import { allSharedComponents, customToast } from "../../../../../shared";
import { CustomStyle } from "../../../../../shared/components/Multi-Select-Custom-Style/CustomStyle";

//You can extract any shared component needed from here.
const { Protect, FormInputWrapper } = allSharedComponents;

const RecipientTab = (props) => {
  const { t } = useTranslation("common");

  const [isValid, setIsValid] = useState(true);
  const [selectedUser, setSelectedUser] = useState([]);
  const [selectedRole, setSelectedRole] = useState([]);
  const [selectedUserGroup, setSelectedUserGroup] = useState([]);
  const [selectedContactType, setSelectedContactType] = useState([]);

  const handleSubmit = (event, values) => {
    if (
      values.emails === "" &&
      (selectedUser === null || (selectedUser && selectedUser.length === 0)) &&
      (selectedRole === null || (selectedRole && selectedRole.length === 0)) &&
      (selectedUserGroup === null ||
        (selectedUserGroup && selectedUserGroup.length === 0)) &&
      selectedContactType.length === 0
    ) {
      customToast(t("please_select_atleast_one_field"), toast.TYPE.ERROR);
      return;
    }
    if (values.emails !== "" && !isValid) {
      return;
    }

    let dataToSend = {
      ...values,
      users: selectedUser,
      userRoles: selectedRole,
      userGroups: selectedUserGroup,
    };
    props.setFormState({ ...props.formState, ...dataToSend });
    props.nextStep();
  };

  const contactTypeHandler = (e) => {
    e.persist();
    const value = parseInt(e.target.value);
    // add to contact type list
    if (e.target.checked) {
      setSelectedContactType([...selectedContactType, value]);
    } else {
      // remove from contact type list
      setSelectedContactType(
        selectedContactType.filter((contactType) => contactType !== value)
      );
    }
  };

  const validate = (e) => {
    const newString = e.target.value;
    const allEmails =
      newString.split(";").length > 0 ? newString.split(";") : newString;
    for (let i = 0; i < newString.split(";").length; i++) {
      // eslint-disable-next-line
      if (!/^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$/.test(allEmails[i].trim())) {
        document.getElementById("email").classList.add("border-danger");
        setIsValid(false);
      } else {
        document.getElementById("email").classList.remove("border-danger");
        setIsValid(true);
      }
    }
    if (newString === "") {
      document.getElementById("email").classList.remove("border-danger");
    }
  };

  useEffect(() => {
    setSelectedUser(props.formState.users);
    setSelectedRole(props.formState.userRoles);
    setSelectedUserGroup(props.formState.userGroups);
    setSelectedContactType(props.formState.contactTypesIds);
    setIsValid(props.formState.emails !== "" ? true : false);
  }, [props.model, props.formState]);

  return (
    <Container>
      <Row>
        <Col>
          <AvForm
            id="RecipientForm"
            className="form"
            onValidSubmit={handleSubmit}
          >
            <div className="tab__height row m-0 tabs_scrollable">
              <FormInputWrapper
                label="user"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_user"
              >
                <Select
                  isMulti
                  styles={CustomStyle}
                  name="userId"
                  options={props.allUsers}
                  value={selectedUser}
                  onChange={(e) => setSelectedUser(e)}
                  maxMenuHeight={200}
                  getOptionLabel={(x) => t(x.userName)}
                  getOptionValue={(x) => x.id}
                  className="z-index3"
                  classNamePrefix=""
                  isDisabled={props.model.disabled}
                />
              </FormInputWrapper>
              <FormInputWrapper
                label="user_groups"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_user_groups"
              >
                <Select
                  isMulti
                  styles={CustomStyle}
                  name="user_groupsId"
                  options={props.allUserGroups}
                  value={selectedUserGroup}
                  onChange={(e) => setSelectedUserGroup(e)}
                  maxMenuHeight={200}
                  getOptionLabel={(x) => t(x.name)}
                  getOptionValue={(x) => x.id}
                  className="z-index2"
                  classNamePrefix=""
                  isDisabled={props.model.disabled}
                />
              </FormInputWrapper>
              <FormInputWrapper
                label="roles"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_roles"
              >
                <Select
                  isMulti
                  styles={CustomStyle}
                  name="rolesId"
                  options={props.allRoles}
                  value={selectedRole}
                  onChange={(e) => setSelectedRole(e)}
                  maxMenuHeight={200}
                  getOptionLabel={(x) => t(x.roleDescription)}
                  getOptionValue={(x) => x.id}
                  className="z-index1"
                  classNamePrefix=""
                  isDisabled={props.model.disabled}
                />
              </FormInputWrapper>
              <FormInputWrapper
                label="alerts_setup_specific_emails"
                itemName="field_alerts_setup_specific_emails"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
              >
                <AvField
                  id="email"
                  type="text"
                  name="emails"
                  className="input-height"
                  onChange={(e) => validate(e)}
                  value={props.formState.emails}
                  disabled={props.model.disabled}
                  placeholder="abc@gmail.com;x@unixfor.gr"
                />
              </FormInputWrapper>
              <div className=" col-md-12 col-sm-12 col-12">
                <div className="form__form-group">
                  <span className="form__form-group-label">
                    {t("contacts_contact_type")}
                  </span>
                  <div className="form__form-group-field">
                    <div className="form__form-group-input-wrap">
                      <Protect
                        itemType={SCREEN_ELEMENT_TYPES.FIELD}
                        itemName="field_contact_type"
                      >
                        <AvCheckboxGroup
                          inline
                          name="contactTypesIds"
                          className="custom_checkbox"
                          value={props.formState.contactTypesIds}
                        >
                          {props.allContactTypes.map((type, i) => (
                            <AvCheckbox
                              key={i}
                              customInput
                              label={type.name}
                              value={type.id}
                              className="chkbox__rtl checkbox-width"
                              onClick={contactTypeHandler}
                              disabled={props.model.disabled}
                            />
                          ))}
                        </AvCheckboxGroup>
                      </Protect>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </AvForm>
          <hr />
          <div className="tabs_spinner">
            <Button
              type="button"
              color="success"
              className="icon btn btn-prev btn-success btn-sm pull-left"
              onClick={props.previousStep}
              disabled={props.model.disabled}
            >
              <p>
                <ChevronLeftIcon /> {t("previous")}
              </p>
            </Button>
            <Button
              type="submit"
              color="success"
              form="RecipientForm"
              className="icon icon--right btn btn-next btn-success btn-sm pull-right"
              disabled={props.model.disabled}
            >
              <p>
                {t("next")} <ChevronRightIcon />
              </p>
            </Button>
          </div>
        </Col>
      </Row>
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => {
  return {
    allUsers: state.user.allUsers,
    allRoles: state.role.allRoles,
    allUserGroups: state.userGroup.allUserGroups,
    allContactTypes: state.contacts.allContactTypes,
    formState: state.alertsSetup.formState,
  };
};

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => {
  return {
    setFormState: (data) => dispatch(alertsSetupActions.setFormState(data)),
  };
};

//mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(RecipientTab);
