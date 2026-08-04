import React, { useEffect, useState } from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import { Container, Row, Col, Button, Input } from "reactstrap";
import { roleConstants } from "../../../Constants";
import { roleActions } from "../../../Redux/Actions";
import { AvForm } from "availity-reactstrap-validation";
import Protect from "../../../../../shared/components/RBAC-HOC/Wrapper";
import {
  GENERIC_CRUD,
  SCREEN_ELEMENT_TYPES,
  SCREEN_ELEMENT_PRIVILIGES,
} from "../../../../../system";

const { COMPONENT_NAME, All_SCREEN_ELEMENTS } = roleConstants;
const { RETRIEVE_All } = GENERIC_CRUD;

const ScreenElements = (props) => {
  const { t } = useTranslation("common");

  const [formFieldList, setFormFieldList] = useState([
    {
      id: 0,
      element: "",
      privilige: SCREEN_ELEMENT_PRIVILIGES.NO_ACCESS,
    },
  ]);

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const handleScreenPriviligesSubmit = () => {
    if (formFieldList.length > 1) {
      const dataToSend = [];
      formFieldList.forEach((x) => {
        const obj = {};
        obj.priviliges = +(x.privilige || SCREEN_ELEMENT_PRIVILIGES.NO_ACCESS);
        obj.roleId = props.roleId;
        obj.screenElementId = +(x.id || 0);
        dataToSend.push(obj);
      });
      props.addElementsToScreen(props.roleId, props.screenId, dataToSend);
      props.setModal(false);
    }
  };

  const handleScreenPrivChange = (e, index) => {
    const { value } = e.target;
    const list = [...formFieldList];
    list[index].privilige = value;
    setFormFieldList(list);
  };

  useEffect(() => {
    if (formFieldList.length === 1 && props.allScreensElements.length) {
      const viewElements = [];
      props.allScreensElements.forEach((s) => {
        viewElements.push({
          id: s.id,
          element: s.screenElementName,
          privilige: SCREEN_ELEMENT_PRIVILIGES.NO_ACCESS,
        });
      });
      setFormFieldList(viewElements);
      props.getElementsItemsByScreenId(props.roleId, props.screenId);
    }
    if (formFieldList.length > 1 && props.selectedScreensElements.length) {
      const list = [...formFieldList];
      props.selectedScreensElements.forEach((r) => {
        const itemIndex = list.findIndex((f) => f.id === r.screenElementId);
        if (itemIndex !== -1) {
          list[itemIndex].privilige =
            r.priviliges || SCREEN_ELEMENT_PRIVILIGES.NO_ACCESS;
        }
      });
      setFormFieldList(list);
    }
    //eslint-disable-next-line
  }, [props.allScreensElements, props.selectedScreensElements]);

  return (
    <React.Fragment>
      <Container>
        <Row>
          <Col>
            <div className="role-card">
              <AvForm onValidSubmit={handleScreenPriviligesSubmit}>
                <div className="form-height-without-tabs scrollable">
                  <div>
                    {formFieldList.map((x, i) => (
                      // eslint-disable-next-line react/no-array-index-key
                      <div key={i}>
                        {x.id ? (
                          <div className="row ml-0 mr-0 mb-2 mt-2">
                            <div className="col-6 mt-1">
                              <span>{t(x.element)}</span>
                            </div>
                            <div className="col-6">
                              <Protect
                                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                                itemName="field_element"
                              >
                                <Input
                                  type="select"
                                  name={`select${i}`}
                                  onChange={(e) => handleScreenPrivChange(e, i)}
                                  value={x.privilige}
                                  className="react-select theme-light react-select__control"
                                  disabled={props.model.disabled}
                                >
                                  <option
                                    value={SCREEN_ELEMENT_PRIVILIGES.NO_ACCESS}
                                  >
                                    {t("no_access")}
                                  </option>
                                  <option
                                    value={SCREEN_ELEMENT_PRIVILIGES.READ_ONLY}
                                  >
                                    {t("read_only")}
                                  </option>
                                  <option
                                    value={
                                      SCREEN_ELEMENT_PRIVILIGES.FULL_CONTROL
                                    }
                                  >
                                    {t("full_control")}
                                  </option>
                                </Input>
                              </Protect>
                            </div>
                          </div>
                        ) : (
                          <h3 className="text-center">
                            {t("No Elements To Show.")}
                          </h3>
                        )}
                      </div>
                    ))}
                  </div>
                </div>
                <hr />
                {spinner(All_SCREEN_ELEMENTS + RETRIEVE_All) > -1 ? (
                  <div className="text-center submit-button">
                    <div className="spinner">
                      <LoadingIcon />
                    </div>
                  </div>
                ) : (
                  <Protect
                    itemType={SCREEN_ELEMENT_TYPES.BUTTON}
                    itemName="btn_element_submit"
                  >
                    <Button
                      type="submit"
                      color="success"
                      className="submit-button"
                      disabled={props.model.disabled}
                    >
                      {t("submit")}
                    </Button>
                  </Protect>
                )}
              </AvForm>
            </div>
          </Col>
        </Row>
      </Container>
    </React.Fragment>
  );
};

const mapStateToProps = (state) => ({
  roleId: state.role.roleId,
  spinnerActions: state.system.spinnerActions,
  allScreensElements: state.role.allScreenElementsItems,
  selectedScreensElements: state.role.roleScreenElementsItems,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addElementsToScreen: (rId, sId, data) =>
    dispatch(roleActions.addElementsToScreen(rId, sId, data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(ScreenElements);
